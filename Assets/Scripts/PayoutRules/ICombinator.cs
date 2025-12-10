using UnityEngine;
using System.Collections.Generic;
public enum BooleanOperator
{
    And,
    Or,
    Not,
    XOR
}

public interface ICombinator : IRule
{
    BooleanOperator Operator { get; }
    IReadOnlyList<IRule> Children { get; }
}
