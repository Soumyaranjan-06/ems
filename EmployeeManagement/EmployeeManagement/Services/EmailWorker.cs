using Azure.Messaging.ServiceBus;
using EmployeeManagement.Models;
using System.Net;
using System.Net.Mail;
using System.Text.Json;

namespace EmployeeManagement.Services
{
    public class EmailWorker : BackgroundService
    {
        private readonly ServiceBusProcessor _processor;
        private readonly IConfiguration _config;

        public EmailWorker(ServiceBusClient client, IConfiguration config)
        {
            _processor = client.CreateProcessor("empqueue");
            _config = config;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _processor.ProcessMessageAsync += HandleMessage;
            _processor.ProcessErrorAsync += ErrorHandler;

            await _processor.StartProcessingAsync();
        }

        private async Task HandleMessage(ProcessMessageEventArgs args)
        {
            var body = args.Message.Body.ToString();
            var emp = JsonSerializer.Deserialize<EmployeeMessage>(body);

            SendEmail(emp);

            await args.CompleteMessageAsync(args.Message);
        }

        private Task ErrorHandler(ProcessErrorEventArgs args)
        {
            Console.WriteLine(args.Exception);
            return Task.CompletedTask;
        }

        //send email
        private void SendEmail(EmployeeMessage emp)
        {
            var host = _config["Smtp:Host"];
            var port = int.Parse(_config["Smtp:Port"]);
            var email = _config["Smtp:Email"];
            var password = _config["Smtp:Password"];
            var enableSsl = bool.Parse(_config["Smtp:EnableSsl"]);

            var mail = new MailMessage();
            mail.From = new MailAddress(email);
            mail.To.Add(emp.Email);
            mail.Subject = "🎉 Welcome to the Team - EMS";

            mail.Body = $@"
     <html>
     <body style='font-family: Arial; line-height:1.6'>

         <h2 style='color:#2c3e50;'>Welcome to the Team 🎉</h2>

         <p>Hi <b>{emp.Name}</b>,</p>

         <p>
             We are excited to welcome you to our organization!  
             Your employee account has been successfully created.
         </p>

         <p>
             You can now access the Employee Portal and start your journey with us.
         </p>

         <h3 style='color:#27ae60;'>Your Details:</h3>

         <ul>
             <li><b>Name:</b> {emp.Name}</li>
             <li><b>Email:</b> {emp.Email}</li>
             <li><b>Password:</b> {emp.Password}</li>
         </ul>

         <p>
             If you have any questions, feel free to contact HR or your reporting manager.
         </p>

         


         <p>Best Regards,

         <b>HR Team</b></p>

         <hr/>
         <small style='color:gray'>
             This is an automated email from Employee Management System.
         </small>

     </body>
     </html>";

            mail.IsBodyHtml = true;


            var smtp = new SmtpClient(host)
            {
                Port = port,
                Credentials = new NetworkCredential(email, password),
                EnableSsl = enableSsl
            };

            smtp.Send(mail);
        }
    }
}
