using MongoDB.Bson.Serialization.Options;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;

namespace Smartin.Jetlag_Server.Services.DataAccess.MongoDB.Serializer
{
    public class GuidDictionarySerializer<TValue> : DictionarySerializerBase<Dictionary<Guid, TValue>?>
    {
        public GuidDictionarySerializer() : base(DictionaryRepresentation.Document)
        {
        }

        protected override Dictionary<Guid, TValue> CreateInstance()
        {
            return new Dictionary<Guid, TValue>();
        }

        public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, Dictionary<Guid, TValue>? value)
        {
            if (value != null)
            {
                Dictionary<string, TValue> dic = value.ToDictionary(d => d.Key.ToString(), d => d.Value);
                BsonSerializer.Serialize<Dictionary<string, TValue>>(context.Writer, dic);
            }
            else
                BsonSerializer.Serialize<object?>(context.Writer, null);
        }
        public override Dictionary<Guid, TValue>? Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
        {
            Dictionary<string, TValue> dic = BsonSerializer.Deserialize<Dictionary<string, TValue>>(context.Reader);
            if (dic == null)
                return null;

            Dictionary<Guid, TValue> ret = new Dictionary<Guid, TValue>();
            foreach (var pair in dic)
            {
                if (!Guid.TryParse(pair.Key, out Guid key))
                    continue;
                ret[key] = pair.Value;
            }
            return ret;
        }
    }
}
