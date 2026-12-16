using System;

namespace App.Scripts.Core.Common
{
    public sealed class ServiceError
    {
        public string Code { get; }
        public Exception Underlying { get; }

        public ServiceError(string code, Exception underlying = null)
        {
            Code = code;
            Underlying = underlying;
        }

        public ServiceError With(Exception underlying) =>
            new(Code, underlying);
    }
}
