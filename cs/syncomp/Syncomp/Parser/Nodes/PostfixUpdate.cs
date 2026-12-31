namespace syncomp
{
    public class PostfixUpdate : AstNode
    {
        public Identifier Parameter { get; }
        public bool IsIncrement { get; }

        public PostfixUpdate(Identifier parameter, SyntaxToken op)
            : base("POSTFIX_UPDATE", op.File, op.Line, op.Column)
        {
            Parameter = parameter;
            IsIncrement = op.Type == SyntaxTokenType.Incr;
            NodeType = ParserContext.NativeTypes.LangInt;
        }
    }
}
