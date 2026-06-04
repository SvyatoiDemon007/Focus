using System;
using System.Collections.Generic;


[Serializable]
public class Score
{
    public int points;
    public int maxPoints;
}

[Serializable]
public class Skin
{
    public string skinName;
    public int price;
}

[Serializable]
public class User
{
    public string nickname;
    public Score score;
    public Skin skin;
    public List<Skin> skins;
}

[Serializable]
public class LoginResponse
{
    public User user;
    public string accessToken;
    public string refreshToken;
}

[Serializable]
public class Room
{
    public string roomId;
    public int lifetime;
    public HashSet<Player>  players;

    [Serializable]
    public class Player
    {
        public string nickname;
        public string skinName;
    }

}