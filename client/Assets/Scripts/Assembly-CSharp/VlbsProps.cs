using System.Collections.Generic;
using System.Text;

public class VlbsProps : Dictionary<object, object>
{
	public VlbsProps()
	{
	}

	private VlbsProps(VlbsProps source)
		: base(source)
	{
	}

	public VlbsProps Clone()
	{
		return new VlbsProps(this);
	}

	public override string ToString()
	{
		StringBuilder builder = new StringBuilder("{");
		foreach (KeyValuePair<object, object> pair in this)
		{
			if (builder.Length > 1)
			{
				builder.Append(", ");
			}
			builder.Append(pair.Key ?? "null");
			builder.Append(": ");
			builder.Append(pair.Value ?? "null");
		}
		return builder.Append('}').ToString();
	}
}
