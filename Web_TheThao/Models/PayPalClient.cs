using PayPalCheckoutSdk.Core;
using PayPalHttp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Web_TheThao.Models
{
    public class PayPalClient
    {
        public static PayPalEnvironment environment()
        {
            string mode = ConfigurationManager.AppSettings["PayPalMode"];

            string clientId = ConfigurationManager.AppSettings["PayPalClientId"];
            string secret = ConfigurationManager.AppSettings["PayPalSecret"];

            if (mode == "Live")
            {
                return new LiveEnvironment(clientId, secret);
            }

            return new SandboxEnvironment(clientId, secret);
        }

        public static PayPalHttpClient client()
        {
            return new PayPalHttpClient(environment());
        }
    }
}