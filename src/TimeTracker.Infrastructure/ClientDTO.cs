using System;
using System.Collections.Generic;
using System.Text;

namespace TimeTracker.Infrastructure;

public sealed record ClientDTO(
  string ClientName,
  int ProjectCount
);
  
