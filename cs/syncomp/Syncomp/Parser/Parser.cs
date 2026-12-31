using System.Collections.Generic;
using System.Linq;

namespace syncomp
{
    public class Parser
    {
        private List<SyntaxToken> tokens;
        public Parser(List<SyntaxToken> tokens)
        {
            // Some binary operators parse their right operand as a single token.
            // Bind postfix operators before those paths split the token list.
            this.tokens = new List<SyntaxToken>(tokens.Count);
            for (var i = 0; i < tokens.Count; i++)
            {
                var token = tokens[i];
                if (token.Type == SyntaxTokenType.Identifier && i + 1 < tokens.Count
                    && (tokens[i + 1].Type == SyntaxTokenType.Incr || tokens[i + 1].Type == SyntaxTokenType.Decr))
                {
                    var previous = i > 0 ? tokens[i - 1].Type : SyntaxTokenType.Unknown;
                    if (int.TryParse(token.Token, out _) || previous == SyntaxTokenType.Identifier
                        || previous == SyntaxTokenType.Incr || previous == SyntaxTokenType.Decr
                        || previous == SyntaxTokenType.Dot || previous == SyntaxTokenType.DerefArrow)
                        throw new ParseException(i, tokens, new List<AstNode>(), "Expected a standalone variable before ++ or --");
                    token = new PostfixToken(token, tokens[++i]);
                }
                this.tokens.Add(token);
            }
        }

        public (ParserContext parserContext, List<AstNode>) Parse()
        {
            var parserContext = new ParserContext();
            var ast = new ParserPath()
                .ParseTokens(this.tokens, parserContext)
                .Where(nd => nd != null)
                .ToList();

            return (parserContext, ast);
        }
    }
}
