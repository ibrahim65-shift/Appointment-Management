using AppointmentManagement.Business.Common.Localization.Auth;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentManagement.Business.Services
{
    public class TestService
    {
        private readonly IStringLocalizer<AuthMessages> _localizer;

        public TestService(IStringLocalizer<AuthMessages> localizer)
        {
            _localizer = localizer;
        }

        public string GetTestMessage()
        {
            return _localizer["InvalidCredentials"];
        }
    }
}
