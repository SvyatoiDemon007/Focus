using System;

[Serializable]
public class RoomCreateRequest
{
    public int duration;
    public RoomCreateRequest(int duration)
    {
        this.duration = duration;
    }
}

[Serializable]
public class RoomUser
{
    public string nickname;
    public int score;
    public string skin;
}

[Serializable]
public class RoomCreateResponse
{
    public string roomId;
    public int lifetime;
    public RoomUser[] players;
}