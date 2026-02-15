namespace Cars
{
    [System.Serializable]
    public class TrailerState
    {
        public string id;
        public bool isPurchased;

        public TrailerState(string id, bool isPurchased)
        {
            this.id = id;
            this.isPurchased = isPurchased;
        }
    }
}