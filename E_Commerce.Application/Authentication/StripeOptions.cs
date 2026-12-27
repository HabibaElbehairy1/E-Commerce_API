using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Authentication
{
    public class StripeOptions
    {
        public string SecretKey { get; set; } = string.Empty;
        public string PublishableKey { get; set; } = string.Empty;
        public string WebhookSecret { get; set; } = string.Empty;
    }
}
