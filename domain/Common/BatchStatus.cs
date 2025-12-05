namespace domain.Common
{
    public static class BatchStatus
    {
        public static readonly string DetailPending = "pending";
        public static readonly string ProcessPending = "pending";

        public static readonly string BatchPrefix = "BATCH-";
        public static readonly string BatchIdDateFormat = "yyyyMMddHHmmssfff";
        public static readonly string CounterKeyPrefix = "item_id:";

        public static readonly string BatchConfigCollectionName = "batch_config";
        public static readonly string BatchProcessCollectionName = "batch_process";
        public static readonly string BatchDetailCollectionName = "batch_detail";
        public static readonly string CounterCollectionName = "counters";
    }
}
