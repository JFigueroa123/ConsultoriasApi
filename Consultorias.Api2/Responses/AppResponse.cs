using Consultorias.Core.CustomEntities;

namespace Consultorias.Api2.Responses
{
    public class AppResponse<T>
    {
        public AppResponse(T data)
        {
            AppData = data;
        }
        //Este constructor asigna tambien el metadata, este lo pueden buscar en el PagedList cuenta con una propiedad metadata
        public AppResponse(T data, Metadata meta)
        {
            AppData = data;
            Meta = meta;
        }

        public T AppData { get; set; }
        public Metadata Meta { get; set; }

    }
}

