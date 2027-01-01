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

	public static string DescribeKeys(VlbsProps props)
	{
		if (props == null || props.Count == 0)
		{
			return "-";
		}
		StringBuilder builder = new StringBuilder();
		foreach (object key in props.Keys)
		{
			if (builder.Length > 0)
			{
				builder.Append(',');
			}
			builder.Append(key ?? "null");
		}
		return builder.ToString();
	}
}
