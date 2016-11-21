namespace Mars.World.Power
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public delegate void Consume(int consumption, int generation = 0);
    public delegate void PowerOff();
    public delegate void PowerOn();
    public delegate void MemberLeft(ICircuitMember member, int posX, int posY);

    public interface ICircuitMember
    {
        event Consume OnConsume;
        event PowerOff OnPowerOff;
        event PowerOn OnPowerOn;
        event MemberLeft OnMemberLeft;
    }
}