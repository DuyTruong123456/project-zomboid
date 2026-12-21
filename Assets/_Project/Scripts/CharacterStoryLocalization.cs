using System.Collections.Generic;
namespace Greywood
{
    public static partial class FieldLocalization
    {
        static readonly Dictionary<string,string> personalVi=new()
        {
            ["Morgan"]="Morgan",["Mara Bell"]="Mara Bell",["Eli Mercer"]="Eli Mercer",["Noa Vale"]="Noa Vale",
            ["Choose survivor"]="Chọn nhân vật",["Choose"]="Chọn",["Selected"]="Đã chọn",["Change"]="Đổi",
            ["County survivor"]="Người sống sót trong hạt",["Clinic aide"]="Trợ lý y tế",["Rail technician"]="Kỹ thuật viên đường sắt",["Forest surveyor"]="Nhân viên khảo sát rừng",
            ["Original travel jacket"]="Áo khoác hành trình gốc",["Canvas satchel and armband"]="Túi vải và băng tay",
            ["Work harness and pouch"]="Dây đeo và túi thợ",["Hood, scarf and map pouch"]="Mũ trùm, khăn và túi bản đồ",
            ["Choose a survivor background. Each begins at the same shelter, with a different past, supplies and optional life story."]="Chọn xuất thân. Mỗi nhân vật bắt đầu tại cùng nơi trú ẩn, nhưng có quá khứ, vật tư và cốt truyện riêng tùy chọn.",
            ["Mara helped patients through Mercy's first crowded nights. The ward staff vanished after lockdown. She needs to know whether any of their work can be salvaged."]="Mara từng chăm sóc bệnh nhân trong những đêm đầu hỗn loạn ở Mercy. Nhân viên khoa biến mất sau lệnh phong tỏa. Cô muốn biết mình còn cứu vãn được công việc của họ hay không.",
            ["Eli maintained the Sawtooth freight signal before the evacuation train never came. His last shift ended with an unfinished delivery and a dark signal."]="Eli từng bảo trì tín hiệu tàu hàng Sawtooth, trước khi chuyến tàu sơ tán không bao giờ đến. Ca trực cuối cùng kết thúc với kiện hàng chưa giao và đèn tín hiệu tắt.",
            ["Noa mapped the Alderbreak trails and kept the ranger notebook. The flood cut the old routes. A safe crossing and useful plants may be all that's left of the last expedition."]="Noa từng lập bản đồ đường mòn Alderbreak và giữ sổ tay kiểm lâm. Lũ lụt cắt đứt lối cũ. Một điểm vượt an toàn và cây thuốc có thể là di sản cuối cùng của đoàn khảo sát.",
            ["Morgan survived the first dark night in a modest shelter. Start with the original county story and discover Greywood at your own pace."]="Morgan sống sót qua đêm đen đầu tiên trong nơi trú ẩn nhỏ. Hãy bắt đầu với cốt truyện gốc và khám phá Greywood theo nhịp riêng.",
            ["First aid rank 1 • Extra bandage and salve • 4 rounds • More fatigue"]="Sơ cứu bậc 1 • Thêm băng và thuốc mỡ • 4 viên đạn • Mệt hơn",
            ["Workshop rank 1 • Two scrap and one plank • 3 rounds • More thirst"]="Chế tạo bậc 1 • Hai phế liệu và một ván • 3 viên đạn • Khát hơn",
            ["Trailcraft rank 1 • Equipped spear and extra water • 2 rounds • More hunger"]="Sinh tồn rừng bậc 1 • Giáo và thêm nước • 2 viên đạn • Đói hơn",
            ["Standard survival kit • 6 rounds • Balanced starting needs"]="Bộ sinh tồn tiêu chuẩn • 6 viên đạn • Nhu cầu ban đầu cân bằng",
            ["The last ward"]="Khoa bệnh cuối cùng",["The unfinished delivery"]="Chuyến hàng còn dang dở",["The trail notebook"]="Sổ tay đường mòn",["Original county story"]="Cốt truyện gốc",
            ["Morgan survived the first dark night in a modest shelter. Before the outbreak, Willow Academy was a familiar landmark. A final roll call may reveal what happened to the neighborhood."]="Morgan sống sót qua đêm tăm tối đầu tiên trong một nơi trú ẩn nhỏ. Trước dịch bệnh, Học viện Willow là một địa điểm quen thuộc. Buổi điểm danh cuối cùng có thể hé lộ chuyện đã xảy ra với khu phố.",
            ["The final roll call"]="Buổi điểm danh cuối cùng",
            ["Read the principal’s key file at Willow Academy"]="Đọc hồ sơ chìa khóa của hiệu trưởng tại Học viện Willow",
            ["Release the barricaded classroom upstairs"]="Mở lớp học bị chặn ở tầng trên",
            ["Search a student desk inside Class 2B"]="Lục tìm một bàn học sinh trong lớp 2B",
            ["Morgan’s roll call: the classroom is open. The old names belong to a neighborhood worth rebuilding."]="Bản điểm danh của Morgan: lớp học đã mở. Những cái tên xưa thuộc về khu phố đáng được xây dựng lại.",
            ["Personal"]="Cá nhân",
            ["Return to the shelter and record your story"]="Trở về nơi trú ẩn và ghi lại câu chuyện",
            ["Read the Mercy admissions note"]="Đọc ghi chú nhập viện tại Mercy",
            ["Restore power and unlock the upstairs pharmacy"]="Khôi phục điện và mở nhà thuốc tầng trên",
            ["Recover an actual medical kit from the pharmacy"]="Lấy một bộ sơ cứu thật từ nhà thuốc",
            ["Read the Sawtooth freight manifest"]="Đọc vận đơn tàu hàng Sawtooth",
            ["Restore workshop power and test the freight signal"]="Khôi phục điện nhà xưởng và thử tín hiệu tàu hàng",
            ["Recover fuel from the unlocked sealed reserve"]="Lấy nhiên liệu từ kho niêm phong đã mở",
            ["Read the ranger cabin notebook"]="Đọc sổ tay trong chòi kiểm lâm",
            ["Survey the far end of the Reedwater boardwalk on foot"]="Đi bộ khảo sát đầu xa của cầu gỗ Reedwater",
            ["Gather forest herbs from an available trail node"]="Hái thảo dược tại điểm thu hái còn hàng",
            ["Personal story completed"]="Đã hoàn thành cốt truyện cá nhân",
            ["Personal report ready • Return to the shelter"]="Báo cáo cá nhân đã sẵn sàng • Trở về nơi trú ẩn",
            ["Mara's ward report: Mercy's work survives in every life we keep safe."]="Báo cáo của Mara: Công việc của Mercy vẫn tồn tại qua từng sinh mạng chúng ta giữ an toàn.",
            ["Eli's manifest is closed: the freight line can serve people again, not an absent evacuation train."]="Vận đơn của Eli đã khép lại: tuyến tàu hàng có thể phục vụ con người lần nữa, thay vì một chuyến sơ tán không đến.",
            ["Noa's notebook is updated: the trails are more than an escape route; they can feed a home."]="Sổ tay Noa đã cập nhật: đường mòn không chỉ là lối thoát, mà còn giúp nuôi sống một mái nhà.",
            ["The story is ready to record."]="Câu chuyện đã sẵn sàng để ghi lại.",
            ["Return home safely to record your story."]="Trở về nhà an toàn để ghi lại câu chuyện.",
            ["File personal report"]="Ghi báo cáo cá nhân",
            ["This is an optional journey alongside the main county story."]="Đây là hành trình tùy chọn bên cạnh cốt truyện chính của hạt."
        };
    }
}
