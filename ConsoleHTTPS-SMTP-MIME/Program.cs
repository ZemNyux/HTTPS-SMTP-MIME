using System;
using System.Net;
using System.Net.Mail;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.Write("Введите название фильма на английском (например, Matrix): ");
        string movieTitle = Console.ReadLine();

        string apiKey = "6c9584a4";

        string url = $"https://www.omdbapi.com/?t={movieTitle}&apikey={apiKey}";

        using (HttpClient client = new HttpClient())
        {
            try
            {
                string jsonResult = await client.GetStringAsync(url);

                Console.WriteLine("\nИнформация о фильме:");
                Console.WriteLine(jsonResult);

                SendEmail(jsonResult);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Ошибка запроса]: {ex.Message}");
            }
        }
    }

    static void SendEmail(string movieInfoText)
    {
        string myEmail = "nikita.gaber2703@gmail.com";
        string appPassword = "mfkhwovyqxpjxtrl";

        string teacherEmail = "sunmeatrich@gmail.com";

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(myEmail);
        mail.To.Add(teacherEmail);
        mail.Subject = "Информация о фильме";

        mail.IsBodyHtml = true;
        mail.Body = $@"
            <h2>Результаты поиска фильма:</h2>
            <p>Салют! Вот запрошенные данные по фильму: </p>
            <pre style='background-color: #f0f0f0; padding: 10px; border-radius: 5px;'>{movieInfoText}</pre>
        ";

        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
        smtp.Credentials = new NetworkCredential(myEmail, appPassword);
        smtp.EnableSsl = true;

        try
        {
            smtp.Send(mail);
            Console.WriteLine("\n[Успех] Письмо отправлено богоподобну учителю!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[К сожалению произошла ошибка отправки]: {ex.Message}");
        }
    }
}