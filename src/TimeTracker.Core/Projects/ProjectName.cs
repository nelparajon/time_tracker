using System;
using System.Collections.Generic;
using System.Text;

namespace TimeTracker.Core.Projects;

public sealed class ProjectName
{
  public const int MaxLength = 200;

  private string _value = null!;
  public string Value => _value;

  private ProjectName() { } // EF

  public ProjectName(string value)
  {
    if (string.IsNullOrWhiteSpace(value))
      throw new ArgumentException("Project name cannot be empty.");

    if (value.Length > MaxLength)
      throw new ArgumentException($"Project name cannot exceed {MaxLength} characters.");

    _value = value;
  }

  public override string ToString() => Value;
}

