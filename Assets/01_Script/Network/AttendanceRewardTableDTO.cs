using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;

// 서버가 보낸 출석 보상 하나. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class AttendanceRewardDTO : IAttendanceRewardData
{
    public int day;
    public string type;
    public int amount;

    // "Gem" 같은 글자를 재화 종류로 바꾼다. 모르는 이름이면 예외로 알린다
    CurrencyType IAttendanceRewardData.Type
    {
        get
        {
            if (Enum.TryParse(type, out CurrencyType result) && result != CurrencyType.Count && Enum.IsDefined(typeof(CurrencyType), result))
            {
                return result;
            }

            throw new InvalidOperationException($"{day}일차: 알 수 없는 재화 종류입니다(지금 값: {type})");
        }
    }

    // 금액
    double IAttendanceRewardData.Amount => amount;
}

// 서버가 보낸 출석 보상 테이블 전체. 서버가 보낸 CSV의 줄들(또는 JSON의 rewards 목록)이 담긴다
[Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> rewards;

    // 서버가 보낸 출석 보상 CSV 글자를 CsvHelper로 읽어 DTO로 만든다. 읽지 못하면 InvalidOperationException으로 알린다
    public static AttendanceRewardTableDTO FromCsv(string csv)
    {
        // 머리줄 이름(day, type, amount)을 같은 이름의 필드에 넣고, 칸 앞뒤 공백은 지운다
        CsvConfiguration config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            MemberTypes = MemberTypes.Fields,
            TrimOptions = TrimOptions.Trim,
        };

        try
        {
            // 글자 맨 앞의 BOM 표시를 떼고, 한 줄씩 읽어 보상 목록으로 만든다
            using (StringReader reader = new StringReader((csv ?? string.Empty).TrimStart('﻿')))
            using (CsvReader csvReader = new CsvReader(reader, config))
            {
                return new AttendanceRewardTableDTO { rewards = csvReader.GetRecords<AttendanceRewardDTO>().ToList() };
            }
        }
        catch (CsvHelperException exception)
        {
            // 머리줄이 없거나 숫자 칸에 글자가 있으면 어디가 틀렸는지 담아 알린다
            throw new InvalidOperationException($"출석 보상 CSV를 읽지 못했습니다. {exception.Message}", exception);
        }
    }
}
