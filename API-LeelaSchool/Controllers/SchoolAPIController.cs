using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;

namespace API_LeelaSchool.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SchoolAPIController : ControllerBase
    {
        private readonly ILogger<SchoolAPIController> _logger;
        private readonly IConfiguration _configuration;

        public SchoolAPIController(ILogger<SchoolAPIController> logger, IConfiguration configuration)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [HttpPost("dummy-test")]
        public IActionResult DummyTest([FromBody] ContactUs contactMessage)
        {
            if (contactMessage == null)
            {
                return BadRequest(new { success = false, message = "Invalid contact message." });
            }

            return Ok(new { success = true, message = "Dummy test received successfully." });
        }

        [HttpPost("send-contact-query")]
        public IActionResult SendContactUsQuery([FromBody] ContactUs contactMessage)
        {
            try
            {
                MailMessage m = new MailMessage();
                SmtpClient sc = new SmtpClient();
                m.From = new MailAddress("postmaster@leelasschool.com");
                m.To.Add("admin@leelasschool.com");
                m.Subject = contactMessage.Subject;
                m.Body = contactMessage.Name + "    " + contactMessage.Phone + "    " + contactMessage.EmailAddress + "    " + contactMessage.Message;
                sc.Host = "mail.leelasschool.com";
                sc.Port = 25;
                sc.Credentials = new System.Net.NetworkCredential("postmaster@leelasschool.com", "smaller_SUN-12cats!");
                sc.EnableSsl = false;
                sc.Send(m);
                return Ok(new { success = true, message = "Email has been sent successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"SendContactUsQuery encountered an error: {ex.Message}");
                return StatusCode(500, new { success = false, message = "An error occurred while processing the request." });
            }
        }
    }
}


