using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.NonPersistentTypes;

namespace Contracts
{
    public interface IConfigurationService {
        Task<myTypes.cls_Configuracion?> GetConfigurationAsync(string? userId = null);
        myTypes.cls_Configuracion GetCurrentConfiguration();
    }
}
