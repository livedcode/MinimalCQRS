using System;
using System.Collections.Generic;
using System.Text;

namespace MinimalCQRS.SampleConsole.Models;

public sealed class UserDto
{
    public int UserId { get; init; }
    public string Email { get; init; } = string.Empty;
}