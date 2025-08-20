#nullable disable
namespace WebAPi.ClearingEntity;

public interface IDbEntity : IEntityObject
{
	DateTime UpdatedAt { set; }
}