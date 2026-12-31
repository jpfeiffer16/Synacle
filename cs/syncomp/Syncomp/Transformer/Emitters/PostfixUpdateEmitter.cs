using System;
using System.Collections.Generic;

namespace syncomp
{
    public class PostfixUpdateEmitter : IEmitter
    {
        public Type Match => typeof(PostfixUpdate);

        public List<string> Transform<T>(T node, Context ctx) where T : AstNode
        {
            var update = node as PostfixUpdate;
            var address = ctx.Variables.Get(update.Parameter.Name).MemoryAddress;
            var register = $"reg{ctx.RegisterLevel}";
            // Addition wraps modulo 32768, so adding 32767 subtracts one.
            var delta = update.IsIncrement ? 1 : 32767;
            return new List<string>
            {
                $"rmem {register} >{address}",
                $"push {register}",
                $"add {register} {register} {delta}",
                $"wmem >{address} {register}",
                $"pop {register}"
            };
        }
    }
}
