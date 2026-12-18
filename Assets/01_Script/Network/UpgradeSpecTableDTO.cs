using System;
using System.Collections.Generic;
using Newtonsoft.Json;

// 서버가 보낸 업그레이드 기획 값 한 줄. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class UpgradeSpecDTO
{
    public string type;
    public string name;
    public string description_format;
    public string cost_currency;
    public double base_cost;
    public double cost_growth_rate;
    public double effect_per_level;
    public int max_level;
}

// 서버가 보낸 업그레이드 기획 값 표 전체. JSON의 specs 목록이 담긴다
[Serializable]
public class UpgradeSpecTableDTO
{
    public List<UpgradeSpecDTO> specs;

    // 서버가 보낸 JSON 글자를 읽어 기획 값 목록으로 바꾼다. 읽지 못하거나 모르는 이름이 있으면 InvalidOperationException으로 알린다
    public static List<UpgradeSpec> ToSpecs(string json)
    {
        // JSON 글자를 DTO로 읽는다. 모양이 틀리면 어디가 틀렸는지 담아 알린다
        UpgradeSpecTableDTO dto;
        try
        {
            dto = JsonConvert.DeserializeObject<UpgradeSpecTableDTO>(json ?? string.Empty);
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"업그레이드 기획 값 JSON을 읽지 못했습니다. {exception.Message}", exception);
        }

        // specs 목록이 없으면 쓸 수 없다
        if (dto == null || dto.specs == null)
        {
            throw new InvalidOperationException("업그레이드 기획 값 JSON에 specs 목록이 없습니다.");
        }

        // 줄마다 "ClickFlat", "Gold" 같은 글자를 종류로 바꿔 기획 값을 만든다
        List<UpgradeSpec> result = new List<UpgradeSpec>();
        foreach (UpgradeSpecDTO row in dto.specs)
        {
            if (row == null)
            {
                throw new InvalidOperationException("업그레이드 기획 값에 비어 있는 줄이 있습니다.");
            }

            UpgradeType type = ParseDefined<UpgradeType>(row.type, "업그레이드 종류");
            CurrencyType costCurrency = ParseDefined<CurrencyType>(row.cost_currency, $"{row.type}의 비용 재화");
            if (costCurrency == CurrencyType.Count)
            {
                throw new InvalidOperationException($"{row.type}: 알 수 없는 비용 재화입니다(지금 값: {row.cost_currency})");
            }

            result.Add(new UpgradeSpec(type, row.name, row.description_format, costCurrency,
                row.base_cost, row.cost_growth_rate, row.effect_per_level, row.max_level));
        }

        return result;
    }

    // 글자를 정의된 enum 값으로 바꾼다. 숫자 글자나 모르는 이름이면 예외로 알린다
    private static T ParseDefined<T>(string text, string what) where T : struct, Enum
    {
        if (!int.TryParse(text, out _) && Enum.TryParse(text, out T value) && Enum.IsDefined(typeof(T), value))
        {
            return value;
        }

        throw new InvalidOperationException($"알 수 없는 {what}입니다(지금 값: {text})");
    }
}
