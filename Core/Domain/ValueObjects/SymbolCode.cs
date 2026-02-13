namespace FunSlot.Core.Domain.ValueObjects
{
    public readonly record struct SymbolCode
    {
        public SymbolCode(string value)
        {
            Value = value?.Trim() ?? string.Empty;
        }

        public string Value { get; }

        public override string ToString()
        {
            return Value;
        }

        public static implicit operator string(SymbolCode code)
        {
            return code.Value;
        }
    }
}
