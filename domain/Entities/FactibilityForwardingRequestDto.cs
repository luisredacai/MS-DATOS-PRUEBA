namespace domain.Entities.Factibility;

public class FactibilityForwardingRequestDto
{
    public List<FactibilityForwardingListDto>? Data { get; set; }
    public class FactibilityForwardingListDto
    {
        public int InIdSimulator { get; set; }
        public int InIdResultado { get; set; }

    }

}

