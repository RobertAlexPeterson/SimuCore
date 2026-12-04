using UnityEngine;

public interface IAgentPolicy
{
    float[] Decide(float[] observations);

}
