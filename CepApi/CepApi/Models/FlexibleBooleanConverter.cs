using System.Text.Json;
using System.Text.Json.Serialization;

namespace CepApi.Models
{
    public class FlexibleBooleanConverter : JsonConverter<bool>
    {
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Caso 1: o JSON trouxe um booleano de verdade -> true / false
            if (reader.TokenType == JsonTokenType.True || reader.TokenType == JsonTokenType.False)
            {
                return reader.GetBoolean();
            }

            // Caso 2: o JSON trouxe uma string -> "true" / "false"
            if (reader.TokenType == JsonTokenType.String)
            {
                string? valor = reader.GetString();
                return bool.TryParse(valor, out bool resultado) && resultado;
            }

            // Qualquer outro formato inesperado: assume "sem erro" (false)
            // em vez de quebrar a aplicação.
            return false;
        }

        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        {
            writer.WriteBooleanValue(value);
        }
    }
}