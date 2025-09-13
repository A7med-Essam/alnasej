namespace AlnaseejErp.Shared.RequestAndResponse
{
    public class GenericResponse<T> : GlobalResponse
    {
        public new T Data { get; set; }
    }
}
