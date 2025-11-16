namespace pediatrics_clinic_api.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    public class BaseController : ControllerBase
    {
        protected readonly ILogger _logger;

        public BaseController(ILogger logger)
        {
            _logger = logger;
        }
    }
}