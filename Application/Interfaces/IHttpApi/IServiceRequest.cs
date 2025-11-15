using Application.DTOs.External;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHttpApi
{
    public interface IServiceRequest
    {
        Task<List<ContractResponse>> GetServices(List<int> serviceIds);
    }
}
