using System.Collections.Generic;
namespace Greywood
{
    public static partial class FieldLocalization
    {
        static readonly Dictionary<string,string> blackoutVi=new()
        {
            ["Pump blackout relief"]="Cứu viện mất điện trạm bơm",
            ["Municipal pump house"]="Nhà trạm bơm thành phố",
            ["Fuel depleted"]="Đã hết nhiên liệu",
            ["Waiting for water delivery"]="Đang chờ cấp nước",
            ["Service restored"]="Dịch vụ đã khôi phục",
            ["Municipal pump service restored"]="Dịch vụ trạm bơm đã khôi phục",
            ["Reclaim the municipal pump house"]="Tái chiếm nhà trạm bơm thành phố",
            ["Restore the pump generator"]="Khôi phục máy phát trạm bơm",
            ["Bring fuel to the municipal pump"]="Mang nhiên liệu đến trạm bơm thành phố",
            ["Wait for a real water delivery"]="Chờ nước được cấp thực tế",
            ["No pump blackout reported"]="Chưa có báo cáo mất điện trạm bơm",
            ["Pump blackout call • Municipal water service stopped"]="Tín hiệu cầu cứu mất điện • Dịch vụ cấp nước đã ngừng",
            ["Pump relief delivered • Awaiting real water flow"]="Đã tiếp tế trạm bơm • Chờ nước chảy thực tế",
            ["The municipal pump was supplying the county, but the generator ran out of fuel. Return to the claimed pump house and use Fuel generator in its Food & water menu. This consumes one real fuel."]="Trạm bơm thành phố đang cấp nước cho hạt thì máy phát hết nhiên liệu. Trở lại nhà trạm bơm đã chiếm và chọn Nạp nhiên liệu máy phát trong mục Thức ăn & nước. Hành động tiêu tốn một đơn vị nhiên liệu thật.",
            ["Fuel delivered. Secure the pump, keep a healthy water worker at the controls, and allow a real distribution cycle. If the tanks are full, make space for raw water."]="Đã tiếp tế nhiên liệu. Bảo vệ trạm bơm, bố trí người khỏe mạnh trực điều khiển và chờ một chu kỳ cấp nước thật. Nếu các bể đầy, hãy tạo chỗ chứa nước thô.",
            ["The pump has delivered water again. The county recorded this once-only restoration. No supplies were created by the mission."]="Trạm bơm đã cấp nước trở lại. Hạt chỉ ghi nhận một lần khôi phục. Nhiệm vụ không tạo thêm vật tư.",
            ["No blackout call yet. An actual working municipal pump must first deliver water, then run out of fuel."]="Chưa có tín hiệu mất điện. Trạm bơm đang hoạt động phải cấp nước thật trước khi hết nhiên liệu.",
            ["Restored once • 2 skill points"]="Đã khôi phục một lần • 2 điểm kỹ năng"
        };
    }
}
