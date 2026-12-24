using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using WorkTracker.Data;
using Microsoft.Data.SqlClient;
using System.DirectoryServices.ActiveDirectory;


namespace WorkTracker.UI;

public enum Severity { Info, Warning, Error }

//code відображається користувачу, технічні деталі будуть під кнопкою Деталі
public sealed record AppMessage(string Code, Severity Severity, string Text, string? Details = null);

public static class Notify
{
    public static void Show(IWin32Window? owner, AppMessage message)
    {
        if (owner is Control cont && cont.InvokeRequired)
        {
            cont.Invoke(new Action(() => Show(owner, message)));
            return;
        }

        using var dialogWindow = new NotificationForm(message);
        dialogWindow.ShowDialog(owner);
    }

    public static void ShowException(IWin32Window? owner, Exception ex) =>
        Show(owner, Messages.FromException(ex));
}

internal sealed class NotificationForm : Form
{
    public NotificationForm(AppMessage message)
    {
        Text = message.Severity switch
        {
            Severity.Error => "Помилка",
            Severity.Warning => "Попередження",
            _ => "Повідомлення"
        };
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(12);

        var systemIcon = message.Severity switch
        {
            Severity.Error => SystemIcons.Error,
            Severity.Warning => SystemIcons.Warning,
            _ => SystemIcons.Information
        };

        var icon = new PictureBox
        {
            Image = systemIcon.ToBitmap(),
            Size = new Size(32, 32),
            SizeMode = PictureBoxSizeMode.StretchImage,
            Margin = new Padding(0, 0, 12, 0)
        };

        var codeLabel = new Label
        {
            Text = message.Code,
            AutoSize = true,
            Font = new Font(Font, FontStyle.Bold)
        };

        var textLabel = new Label
        {
            Text = message.Text,
            AutoSize = true,
            MaximumSize = new Size(380, 0), //великий текст буде розбиватися на рядки
            Margin = new Padding(3, 4, 3, 8)
        };

        var details = new TextBox
        {
            Text = message.Details ?? string.Empty,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Width = 380,
            Height = 100,
            Visible = false
        };

        var content = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true
        };
        content.Controls.AddRange(new Control[] { codeLabel, textLabel, details });
    
        var okButton = new Button { Text = "OK", DialogResult = DialogResult.OK, AutoSize = true, MinimumSize = new Size(80, 0) };
        var copyButton = new Button { Text = "Копіювати", AutoSize = true, Visible = message.Details is not null };
        var detailsButton = new Button { Text = "Деталі v", AutoSize = true, Visible = message.Details is not null };
        AcceptButton = okButton;
        CancelButton = okButton;

        detailsButton.Click += (_, _) =>
        {
            details.Visible = !details.Visible;
            detailsButton.Text = details.Visible ? "Деталі ^" : "Деталі v";
        };

        copyButton.Click += (_, _) =>
        {
            try { Clipboard.SetText($"{message.Code}: {message.Text}\r\n{message.Details}"); }
            catch (System.Runtime.InteropServices.ExternalException) { /*за умови що буфер зайнятий іншою програмою*/}
        };

        var buttons = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft, // список кнопок буде починатися з правої сторони
            AutoSize = true,
            Dock = DockStyle.Fill
        };

        buttons.Controls.AddRange(new Control[] { okButton, copyButton, detailsButton });

        var root = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 2,
            AutoSize = true,
            Dock = DockStyle.Fill
        };
        root.Controls.Add(icon, 0, 0);
        root.Controls.Add(content, 1, 0);
        root.Controls.Add(buttons, 0, 1);
        root.SetColumnSpan(buttons, 2);
        Controls.Add(root);
    }
}

public static class Messages
{
    public static AppMessage FromConnection(ConnectionError error, string? details = null) => error switch
    {
        ConnectionError.ServerEmpty => new("ERR-101", Severity.Warning, "Введіть адресу сервера.", details),
        ConnectionError.ServerFormatInvalid => new("ERR-102", Severity.Warning, "Невірний формат адреси. Приклади: 192.168.2.110,1433 або SERVERNAME\\SQLEXPRESS.", details),
        ConnectionError.ServerUnreachable => new("ERR-103", Severity.Error, "Сервер недоступний, перевірте адресу, порт і брандмауер.", details),
        ConnectionError.Timeout => new("ERR-104", Severity.Error, "Сервер не відповів вчасно.", details),
        ConnectionError.ServiceLoginFailed => new("ERR-105", Severity.Error, "Не вдалося підключитися до бази. Помилка налаштування застосунку.", details),
        ConnectionError.DatabaseNotFound => new("ERR-106", Severity.Error, "Базу WorkTracker не знайдено на цьому сервері.", details),
        ConnectionError.NoExecutePermission => new("ERR-107", Severity.Error, "Немає дозволу на виконання процедур. Зверніться до адміністратора.", details),
        ConnectionError.SchemaNotInstalled => new("ERR-108", Severity.Error, "Базу знайдено, але в ній немає потрібних процедур.", details),
        _ => new("ERR-109", Severity.Error, "Невідома помилка підключення", details)
    };

    public static AppMessage LoginEmpty => new("ERR-208", Severity.Warning, "Введіть логін і пароль.");
    public static AppMessage NoProjects => new("ERR-209", Severity.Info, "Вам не призначено жодного проєкту. Зверніться до адміністратора.");
    public static AppMessage ProjectNotSelected => new("ERR-210", Severity.Warning, "Оберіть проєкт зі списку.");

    public static AppMessage FromException(Exception ex) => ex switch
    {
        SqlException sql => FromSql(sql),
        _ => new("ERR-900", Severity.Error, "Непередбачена помилка", ex.ToString())
    };

    public static AppMessage ProjectNameEmpty => new("ERR-401", Severity.Warning, "Введіть назву проєкту.");
    public static AppMessage ResponsibleNotSelected => new("ERR-402", Severity.Warning, "Оберіть відповідального за проєкт зі списку.");
    public static AppMessage ProjectDatesInvalid => new("ERR-403", Severity.Warning, "Дата завершення не може бути раніше дати початку.");

    //обробка повідомлень до таблиці проєкту
    public static AppMessage InvalidNumber => new("ERR-413", Severity.Warning, "Номер має вигляд 1 (задача) або 1.1 (підзадача).");
    public static AppMessage DuplicateNumber => new("ERR-410", Severity.Warning, "Такий номер уже використовується");
    public static AppMessage NumberSequenceInvalid => new("ERR-417", Severity.Warning, "Номер має бути наступним після останнього номера.");
    public static AppMessage ParentMissing => new("ERR-412", Severity.Warning, "Спочатку створыть задачу-батька з таким номером.");
    public static AppMessage TypeChange => new("ERR-411", Severity.Warning, "Не можна перетворити задачу на підзадачу або навпаки");
    public static AppMessage TaskLimit => new("ERR-406", Severity.Warning, "Досягнуто ліміт задач проєкту");
    public static AppMessage SubtaskLimit => new("ERR-407", Severity.Warning, "Досягнуто ліміт підзадач для цієї задачі");
    public static AppMessage InvalidDate => new("ERR-414", Severity.Warning, "Невірна дата. Формат: ДД.ММ.РРРР");
    public static AppMessage DatesOrder => new("ERR-415", Severity.Warning, "Дата завершненя раніше дати початку.");
    public static AppMessage DuplicateEmployeeForSubtask => new("ERR-416", Severity.Warning, "Працівник уже призначений на підзадачу з такою самою назвою та плановими датами.");
    public static AppMessage DatesOutOfRange => new("ERR-408", Severity.Warning, "Дати виходять за межі задачі або проєкту, або кінець раніше початку.");
    public static AppMessage ProjectSecure => new("ERR-207", Severity.Warning, "Цей проєкт захищений від змін. Зверніться до адміністратора.");

    //серверні помилки throw 5000x з процедур, текст з'являється по номеру, а не з серверного повідомлення
    public static AppMessage FromSql(SqlException ex)
    {
        string details = $"SQL {ex.Number}: {ex.Message}";
        return ex.Number switch
        {
            50001 => new("ERR-201", Severity.Warning, "Невірний логін або пароль.", details),
            50002 => new("ERR-202", Severity.Warning, "Сесія закінчилася. Увійдіть знову, незбережені зміни не втрачено, поки застосунок не вимкнено.", details),
            50003 => new("ERR-203", Severity.Warning, "Недостатньо прав для цієї дії.", details),
            50007 => new("ERR-204", Severity.Warning, "У вас немає доступу до цього проєкту.", details),
            50008 => new("ERR-205", Severity.Warning, "Ви можете змінювати статус лише власних робіт.", details),
            50010 => new("ERR-206", Severity.Warning, "Зняти захист проєкту може лише адміністратор.", details),
            50011 => new("ERR-207", Severity.Warning, "Цей проєкт захищещний від змін. Зверніться до адміністратора.", details),
            50004 => new("ERR-301", Severity.Error, "Запис не знайдено. Можливо, його видалили.", details),
            50006 => new("ERR-302", Severity.Warning, "Запис змінив інший користувач. Оновіть дані.", details),
            50009 => new("ERR-303", Severity.Warning, "Статус задачі обчислюється з її підзадач.", details),
            50012 => new("ERR-304", Severity.Warning, "Не можна прибрати учасника, оскільки за ним закріплені роботи цього проєкту.", details),
            50013 => new("ERR-305", Severity.Warning, "Створювача проєкту не можна прибрати з учасників.", details),
            -2 => new("ERR-104", Severity.Error, "Сервер не відповів вчасно.", details),
            2 or 5 or 40 or 53 or 258 or 10061 or 11001 or -1
            => new("ERR-103", Severity.Error, "Сервер недоступний. Перевірте мережу та підключення.", details),
            _ => new("ERR-900", Severity.Error, "Помилка база даних.", details)
        };
    }
}