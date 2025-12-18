namespace CFMSystem.Models {
    public class FilterGroup {
        public int Value { get; set; } // Change to int to match the JSON data
        public string Text { get; set; }
    }

    public class JobCode {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int LabelId { get; set; }
        public string Label { get; set; }
        public int MaterialId { get; set; }
        public string Material { get; set; }
        public int? EstimationTime { get; set; }
        public int CurrencyId { get; set; }
        public string Currency { get; set; }
        public double UnitPrice { get; set; }
        public int MeasurementUnitId { get; set; }
        public string MeasurementUnit { get; set; }
        public bool IsActiveData { get; set; }
    }

    public class Data {
        public int GroupId { get; set; }
        public string Group { get; set; }
        public List<JobCode> JobCodes { get; set; }
    }

    public class JobCodeListModel {
        public MetadataListModel Metadata { get; set; }
        public List<Data> Data { get; set; }
    }

    public class JobCodeFilterModel {
        public List<FilterGroup> Groups { get; set; } // Renamed to FilterGroup
        public bool ShowDeletedData { get; set; }
    }
}
