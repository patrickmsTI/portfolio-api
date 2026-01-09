using System;
using System.Collections.Generic;
using System.Text;

namespace PortfolioAPI.Application.Common.Interfaces;

public interface IConfigRepository
{
    Task SaveHomePhotosAsync(List<string> ids);
    Task<List<string>> GetHomePhotosAsync();
}
