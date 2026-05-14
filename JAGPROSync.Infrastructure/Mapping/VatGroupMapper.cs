namespace JAGPROSync.Infrastructure.Mapping
{
    public static class VatGroupMapper
    {
        public static char MapInitGroupToJAGPROVat(char initVat)
        {
            return initVat switch
            {
                'A' => 'A',
                'B' => 'B',
                'C' => 'G',
                'D' => 'D',
                'E' => 'E',
                'F' => 'C',
                'H' => 'F',
                _ => throw new ArgumentException($"Unsupported VAT group: {initVat}")
            };
        }
    }
}
