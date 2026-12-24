using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedOtusHome
{
    /// <summary>
    /// Разбирает текстовую команду вида "COMMAND KEY [VALUE]" без выделения памяти.
    /// </summary>
    public static class CommandParser
    {
        /// <summary>
        /// Делит вход на команду, ключ и значение. Лишние пробелы между аргументами игнорируются.
        /// </summary>
        public static ParsedCommand Parse(ReadOnlySpan<byte> input)
        {
            var command = NextField(input, out var rest);
            var key = NextField(rest, out rest);
            var len = NextField(rest, out rest);
            var value = NextField(rest, out _);

            return command.IsEmpty || len.IsEmpty
                ? default
                : new ParsedCommand(command, key, len, value);
        }

        /// <summary>
        /// Возвращает поле до следующего пробела.
        /// </summary>
        /// <param name="input">Строка, из которой читается поле.</param>
        /// <param name="rest">Остаток</param>
        private static ReadOnlySpan<byte> NextField(ReadOnlySpan<byte> input, out ReadOnlySpan<byte> rest)
        {
            input = input.TrimStart((byte)' ');                                                                                                                                                                                          
            int space = input.IndexOf((byte)' ');                                                                                                                                                                                        
            if (space < 0)                                                                                                                                                                                                               
            {                                                                                                                                                                                                                            
                  rest = default;                                                                                                                                                                                                          
                  return input;                                                                                                                                                                                                            
            }                                                                                                                                                                                                                            
                                                                                                                                                                                                                                           
            rest = input.Slice(space + 1);                                                                                                                                                                                               
            return input.Slice(0, space);
        }
    }

    /// <summary>
    /// Результат разбора команды
    /// </summary>
    public readonly ref struct ParsedCommand(ReadOnlySpan<byte> command, ReadOnlySpan<byte> key,ReadOnlySpan<byte> len, ReadOnlySpan<byte> value)
    {
        /// <summary>Имя команды, например SET или GET.</summary>
        public ReadOnlySpan<byte> Command { get; } = command;

        /// <summary>Ключ, к которому применяется команда.</summary>
        public ReadOnlySpan<byte> Key { get; } = key;
        
        public ReadOnlySpan<byte> Len { get; } = len;

        /// <summary>Значение; пустое, если команда его не содержит.</summary>
        public ReadOnlySpan<byte> Value { get; } = value;
    }
}
