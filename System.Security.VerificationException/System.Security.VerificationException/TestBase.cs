using Common;
using FakeItEasy;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System.Security.VerificationException
{
    public class TestBase
    {
        protected IServiceCollection _serviceCollection;
        protected IRandomNumberService _randomNumberService;
        protected IRandomNumberService2 _randomNumberService2;

        protected IServiceProvider? _di;

        public TestBase()
        {
            _serviceCollection = new ServiceCollection();

            _randomNumberService = BuildPartialMock<IRandomNumberService, RandomNumberService>();
            _randomNumberService2 = BuildPartialMock<IRandomNumberService2, RandomNumberService2>();
        }

        protected TC BuildPartialMock<TI, TC>(params object[] args)
            where TI : class
            where TC : class, TI
        {
            var result = A.Fake<TC>(_ => _.WithArgumentsForConstructor(args));
            A.CallTo(result).CallsBaseMethod();

            _serviceCollection.AddSingleton<TI>(result);

            return result;
        }

        protected void BuildDi()
        {
            _di = _serviceCollection.BuildServiceProvider();
        }
    }
}
