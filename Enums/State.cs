namespace TodoWithSRPAndDIP.Enums
{
    //[Flags] avec ça on doit utiliser par exemple TODO =1 , DOING = 2 , DONE = 4 on fait la multiplication par 2 dans ce cas 
    public enum State
    {
        TODO =0 , DOING =1 , DONE=2
    }
}
