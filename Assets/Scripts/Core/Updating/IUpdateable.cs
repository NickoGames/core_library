using System;

namespace Core.Updating
{
    public interface IUpdateable
    {
	    void Update(TimeSpan deltaTime);
    }
}
