using System;
using System.Collections.Generic;
using System.Text;


namespace TylerSupportPortal.Tests.Configuration;

public class ApiConfiguration
{
    public ApiEnvironment Environment { get; }

    public string BaseUrl { get; }

    public ApiConfiguration(
        ApiEnvironment environment,
        string baseUrl)
    {
        Environment = environment;
        BaseUrl = baseUrl;
    }
    
}



