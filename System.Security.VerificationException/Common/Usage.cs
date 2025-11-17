using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace Common
{
    public class Usage
    {
        public enum Test
        {
                       Slow = 0,
            Fast = 1,
            Min = Slow,
            Max = Fast + 1
        }


        protected readonly IRandomNumberService _randomNumberService;

        public Usage(IServiceProvider serviceProvider)
        {
            _randomNumberService = serviceProvider.GetRequiredService<IRandomNumberService>();
        }

        public T[] BuildStimulusList<T>()
            where T: Enum
        {
            var items = _randomNumberService.BuildStimulusList(2, 0, 1);
            return items as T[];
        }
    }
}
