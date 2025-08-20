# Clearing Db Entity by algorithm

## using on Entities with updated_at property

[ClearAlgorithmAttribute](ClearAlgorithmAttribute.cs) has 2 constructors.
- First constructor using by default changing values (like simple value types or strings).
  It has 2 parameters, first parameter is a new value, second it is list of algorithms.
- Second constructor using for setting up values by __public static methods__.
  For example in [ClearingAlgorithm](ClearingAlgorithm.cs) has default static method which you can use or if you need a custom or new
  method you can make it inside your project instead of proposed.
  First parameter it is a class where has this public static method, second method name and list of trigger codes.


```c#
public class Person : IDbEntity
{
	[ClearAlgorithm("none")]
	public string SecondName { get; set; }

	[ClearAlgorithm("none@none", "DELETING")]
	public string Email { get; set; }

	[ClearAlgorithm(null, "DELETING")]
	public DateTime? BirthDate { get; set; }

	[ClearAlgorithm(null, "DELETING")]
	public JsonDocument SomeJsonDocument { get; set; }

	[ClearAlgorithm(null, "DELETING")]
	public DateTime UpdatedAt { get; set; }

	[ClearAlgorithm(typeof(PhoneNumberClearing), nameof(PhoneNumberClearing.Clear), "RESET_PHONE_NUMBER")]
	public string PhoneNumber { get; set; }
}

// clear fields only with DELETING algorithm 
static void Main()
{
	var person = GetPerson();
	var algorithm = "DELETING";

	bool cleared = person.ClearDbEntity(algorithm);

	if (cleared)
	{
		Console.WriteLine("successfully cleared db entity");
	}

	// updated_at was updated automatically

	dbContext.SaveChanges();
}

// clear all fields with SecondName
static void Main2()
{
	var person = GetPerson();

	bool cleared = person.ClearDbEntity();

	 // updated_at was updated automatically

	dbContext.SaveChanges();
}

public static class PhoneNumberClearing
{
	public static object Clear(object value)
	{
		return "+0000000000000";
	}
}

static void Main3()
{
	var person = GetPerson();
	var algorithm = "RESET_PHONE_NUMBER";

	bool cleared = person.ClearEntityObject(algorithm);

	if (cleared)
	{
		Console.WriteLine("successfully cleared entity object");
	}

	dbContext.SaveChanges();
}
```
