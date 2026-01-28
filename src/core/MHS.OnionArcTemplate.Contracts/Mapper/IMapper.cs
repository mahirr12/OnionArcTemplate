using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MHS.OnionArcTemplate.Contracts.Mapper
{
    public interface IMapper<TSource, TDestination>
    {
        Task<TDestination> MapAsyc(TSource source);
        IEnumerable<TDestination> Map(IEnumerable<TSource> sourceList);
    }

}
