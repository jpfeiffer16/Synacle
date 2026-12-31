namespace syncomp
{
    internal class PostfixToken : SyntaxToken
    {
        public SyntaxToken Operator { get; }

        public PostfixToken(SyntaxToken identifier, SyntaxToken op)
        {
            Type = identifier.Type;
            Token = identifier.Token;
            File = identifier.File;
            Line = identifier.Line;
            Column = identifier.Column;
            Index = identifier.Index;
            Operator = op;
        }
    }
}
