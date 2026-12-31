using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace syncomp.Tests
{
    [TestClass]
    public class PostfixUpdateTests
    {
        [DataTestMethod]
        [DataRow("++", 1)]
        [DataRow("--", 32767)]
        public void RightOperandUpdatesTheVariableButYieldsTheOldValue(string op, int delta)
        {
            var code = $"int i = 7; int a = 3 + i{op};";
            var nodes = Parse(code);
            Assert.AreEqual(0, new Checker(nodes).Check().Count);

            var ctx = new Context();
            var lines = new Transformer(nodes, ctx).Transform();
            var address = ctx.Variables.Get("i").MemoryAddress;
            var start = lines.IndexOf($"rmem reg1 >{address}");
            Assert.IsTrue(start >= 0);
            CollectionAssert.AreEqual(new[]
            {
                $"rmem reg1 >{address}",
                "push reg1",
                $"add reg1 reg1 {delta}",
                $"wmem >{address} reg1",
                "pop reg1",
                "add reg0 reg0 reg1"
            }, lines.GetRange(start, 6));
        }

        [TestMethod]
        public void PostfixWorksInForIncrementor()
        {
            var code = "for (int i = 0; i < 4; i++) {}";
            var nodes = Parse(code);
            Assert.AreEqual(0, new Checker(nodes).Check().Count);
            Assert.IsInstanceOfType(((For)nodes.Single()).Incrementor.Single(), typeof(PostfixUpdate));
        }

        [DataTestMethod]
        [DataRow("int i; i++ * 2;", typeof(Multiplication))]
        [DataRow("int i; i-- & 1;", typeof(BitwiseAnd))]
        public void PostfixIsAnExpression(string code, System.Type operation)
        {
            Assert.IsInstanceOfType(Parse(code).Last(), operation);
        }

        [DataTestMethod]
        [DataRow("int a = 2 * missing++;", DiagnosticCode.UnknownVariable)]
        [DataRow("!missing++;", DiagnosticCode.UnknownVariable)]
        [DataRow("int a = 2 + (missing++ & 1);", DiagnosticCode.UnknownVariable)]
        [DataRow("string s; int a = 3 + s--;", DiagnosticCode.InvalidTypes)]
        public void CheckPostfixOperands(string code, DiagnosticCode expected)
        {
            Assert.AreEqual(expected, new Checker(Parse(code)).Check().Single().Code);
        }

        [TestMethod]
        public void AConstantCannotBeUpdated()
        {
            Assert.ThrowsException<ParseException>(() => Parse("int a = 1++;"));
        }

        private static System.Collections.Generic.List<AstNode> Parse(string code)
        {
            var tokens = new Lexer(code).Lex().Where(t => t.Type != SyntaxTokenType.Space).ToList();
            return new Parser(tokens).Parse().Item2;
        }
    }
}
