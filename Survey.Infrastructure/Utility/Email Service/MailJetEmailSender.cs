using Mailjet.Client;
using Mailjet.Client.Resources;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Survey.Infrastructure.Utility.Email_Service
{
    public class MailJetEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public MailJetEmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var mailJetOptions = _configuration.GetSection("MailJet").Get<MailJetOptions>();
            if (mailJetOptions == null ||
                string.IsNullOrWhiteSpace(mailJetOptions.ApiKey) ||
                string.IsNullOrWhiteSpace(mailJetOptions.SecretKey) ||
                string.IsNullOrWhiteSpace(mailJetOptions.Email))
            {
                throw new InvalidOperationException("MailJet is not configured. Set MailJet:ApiKey, MailJet:SecretKey, and MailJet:Email.");
            }

            string admin_email = mailJetOptions.Email;
            MailjetClient client = new MailjetClient(mailJetOptions.ApiKey, mailJetOptions.SecretKey)
            {
                Version = ApiVersion.V3_1,
            };
            MailjetRequest request;

            if (subject.StartsWith("New Survey"))
            {
                request = new MailjetRequest
                {
                    Resource = Send.Resource,
                }
              .Property(Send.Messages, new JArray {
                 new JObject {
                  {
                   "From",
                   new JObject {
                    {"Email",admin_email },
                    {"Name", admin_email}
                   }
                  }, {
                   "To",
                   new JArray {
                    new JObject {
                     {
                      "Email",
                      email
                     }, {
                      "Name",
                      "Student"
                     }
                    }
                   }
                  }, {
                   "Subject",
                   subject
                  }, {
                   "HTMLPart",
                    htmlMessage
                     },
                 }
            });
               
            }
            else if (subject.StartsWith("Results for survey"))
            {
                request = new MailjetRequest
                {
                    Resource = Send.Resource,
                }
              .Property(Send.Messages, new JArray {
                 new JObject {
                  {
                   "From",
                   new JObject {
                    {"Email",admin_email },
                    {"Name", admin_email}
                   }
                  }, {
                   "To",
                   new JArray {
                    new JObject {
                     {
                      "Email",
                      email
                     }, {
                      "Name",
                      "USERS"
                     }
                    }
                   }
                  }, {
                   "Subject",
                   subject
                  }, {
                   "HTMLPart",
                    htmlMessage
                     },
                 }
            });

            }
            else
            {
                request = new MailjetRequest
                {
                    Resource = Send.Resource,
                }
                .Property(Send.Messages, new JArray {
                     new JObject {
                  {
                   "From",
                   new JObject {
                    {"Email",admin_email},
                    {"Name", admin_email}
                   }
                  }, {
                   "To",
                   new JArray {
                    new JObject {
                     {
                      "Email",
                      email
                     }, {
                      "Name",
                      email
                     }
                    }
                   }
                  }, {
                   "Subject",
                   subject
                  }, {
                   "HTMLPart",
                    htmlMessage
                     },
                 }
              });
            }

            await client.PostAsync(request);
       
        }
    }
}

