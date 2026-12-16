namespace App.Scripts.Core.Common
{
    public static class LocalStorageErrors
    {
        public static readonly ServiceError WriteFailed = new(ServiceErrorCodes.LOCAL_STORAGE_WRITE_FAILED);
        public static readonly ServiceError ReadFailed = new(ServiceErrorCodes.LOCAL_STORAGE_READ_FAILED);
    }
}
