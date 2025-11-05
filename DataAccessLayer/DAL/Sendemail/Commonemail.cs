using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using DesignTicketing_system.Models;

namespace DesignTicketing_system.DataAccessLayer.DAL.Sendemail
{
    public class Commonemail
    {
        public void SendEmail(string Tomail, string CCmail, string Bccmail, string body, string Subject)
        {
            try
            {
                var fromEmail = new MailAddress("ITSupportuat@cylsys.com", "ITSupportuat");//ITSupport@cylsys.com
                string fromPassword = "Cylsys@2";  //Cylsys@2

                var smtp = new SmtpClient
                {
                    Host = "smtp.office365.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromEmail.Address, fromPassword)
                };

                string emailBody = body;

                using (var message = new MailMessage())
                {
                    message.From = fromEmail;
                    message.Subject = "Re: " + Subject;
                    message.Body = emailBody;
                    message.IsBodyHtml = true;

                    if (!string.IsNullOrWhiteSpace(Tomail))
                    {
                        foreach (var to in Tomail.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            message.To.Add(to.Trim());
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(CCmail))
                    {
                        foreach (var cc in CCmail.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            message.CC.Add(cc.Trim());
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(Bccmail))
                    {
                        foreach (var bcc in Bccmail.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            message.Bcc.Add(bcc.Trim());
                        }
                    }
                    // message.Headers.Add("In-Reply-To", Subject);
                    // message.Headers.Add("References", Subject);

                    smtp.Send(message);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Email could not be sent.", ex);
            }
        }


        public void SendEmail2(emailmodel em)
        {
            try
            {
                var fromEmail = new MailAddress("ITSupport@cylsys.com", "ITSupport");//ITSupport@cylsys.com
                string fromPassword = "Cylsys@2";  //Cylsys@2

                var smtp = new SmtpClient
                {
                    Host = "smtp.office365.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromEmail.Address, fromPassword)
                };

                string emailBody = em.body;

                using (var message = new MailMessage())
                {
                    message.From = fromEmail;
                    message.Subject = "Re: " + em.subject;
                    message.Body = emailBody;
                    message.IsBodyHtml = true;

                    if (!string.IsNullOrWhiteSpace(em.tomail))
                    {
                        foreach (var to in em.tomail.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            message.To.Add(to.Trim());
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(em.CCmail))
                    {
                        foreach (var cc in em.CCmail.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            message.CC.Add(cc.Trim());
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(em.Bccmail))
                    {
                        foreach (var bcc in em.Bccmail.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            message.Bcc.Add(bcc.Trim());
                        }
                    }
                    // message.Headers.Add("In-Reply-To", Subject);
                    // message.Headers.Add("References", Subject);

                    smtp.Send(message);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Email could not be sent.", ex);
            }
        }

    }
}