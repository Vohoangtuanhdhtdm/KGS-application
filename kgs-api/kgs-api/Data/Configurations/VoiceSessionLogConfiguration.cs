using kgs_api.Domain.Entity.SubEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace kgs_api.Data.Configurations
{
    public class VoiceSessionLogConfiguration : IEntityTypeConfiguration<VoiceSessionLog>
    {
        public void Configure(EntityTypeBuilder<VoiceSessionLog> b)
        {
            b.ToTable("VoiceSessionLogs");
            // Trang quản trị chỉ đọc 14 ngày gần nhất.
            b.HasIndex(x => x.CreatedAt);
        }
    }
}
