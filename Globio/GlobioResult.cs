namespace Globio {
    public class GlobioResult<T> {
        public T Data { get; set; }
        public GlobioException Error { get; set; }
        public bool IsSuccess => Error == null;
    }
}
