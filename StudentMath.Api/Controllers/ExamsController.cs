using Microsoft.AspNetCore.Mvc;
using StudentMath.Application.DTO;
using StudentMath.Application.Interfaces;
using StudentMath.Application.Enum;
using StudentMath.Application.Common;

namespace QuipuTask.Controllers
{
    [ApiController]
    [Route("api/exams")]
    public class ExamsController : ControllerBase
    {
        private readonly IExamProcessingService _processingService;
        private readonly IStudentService _studentService;

        public ExamsController(IExamProcessingService processingService, IStudentService studentService)
        {
            _processingService = processingService;
            _studentService = studentService;
        }

        [HttpGet("test")]
        public async Task<IActionResult> TestingService()
        {
            await _studentService.GetStudentExamResultsAsync(new Guid());
            return Ok();
        }

        [HttpPost("arrayPairSum")]
        public int ArrayPairSum(int[] nums)
        {
            Array.Sort(nums);

            var sum = 0;
            for(var i = 0; i < nums.Length; i = i+2)
            {
                sum += nums[i];    
            }

            return sum;
        }

        [HttpPost("arrayPairSumLoni")]
        public int arrayPairSumLoni(int[] nums)
        {
            int sum = 0;
            int i = 0;
            int j = 1;

            if (nums.Length == 1) {
                return nums[0];
            }

            for (; j < nums.Length; i+=2, j+=2)
            {
                sum += nums[i] < nums[j] ? nums[i] : nums[j];
            }

            return sum;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadExam([FromBody] UploadExamRequest request)
        {
            var exams = await _processingService.ProcessXml(request.XmlContent, null, ExamProcessingMode.Preview);

            return Ok(exams);
        }


        [HttpPost("OneDigit")]
        public int SingleNumber(int[] nums)
        {
            int result = 0;

            foreach (var num in nums)
            {
                result ^= num;
            }

            return result;
        }

        [HttpPost("Loni")]
        public int AddDigits(int num)
        {
            // Detyre easy, marre t koft 💯💯💯 !!!
            if (num < 10)
            {
                return num;
            }
            int[] lista = num.ToString().Select((e) => int.Parse(e.ToString())).ToArray();
            int x = 0;
            foreach (var digit in lista)
            {
                x += digit;
            }
            num = AddDigits(x);

            return num;
        }

        [HttpPost("test")]
        public int Test(int[] nums)
        {
            var duplicateNumbers = new List<int>();
            int count = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                var number = nums[i];

                if (!duplicateNumbers.Contains(number))
                {
                    duplicateNumbers.Add(nums[i]);
                    nums[count] = nums[i];
                    count++;
                }
            }

            return count;

            /*
             public class Solution {
    public int RemoveDuplicates(int[] nums) {
        if (nums.Length == 0) return 0;

        int slow = 0;

        for (int fast = 1; fast < nums.Length; fast++)
        {
            if (nums[fast] != nums[slow])
            {
                slow++;
                nums[slow] = nums[fast];
            }
        }

        return slow + 1;
    }
}
*/
        }

        [HttpPost("test1")]
        public int[] PlusOne(int[] digits)
        {
            for (int i = digits.Length - 1; i >= 0; i--)
            {
                if (digits[i] < 9)
                {
                    digits[i]++;
                    return digits;
                }

                digits[i] = 0;
            }

            int[] result = new int[digits.Length + 1];
            result[0] = 1; 

            return result;
        }

        [HttpPost("t3")]
        public void Merge([FromBody] BRequest req)
        {
            int[] newArray = new int[req.m + req.n];

            Array.Copy(req.nums1, newArray, req.m);
            Array.Copy(req.nums2, 0, newArray, req.m, req.n);

            req.nums1 = newArray;

            for (int i = 0; i < req.nums1.Length; i++)
            {
                if ((i < req.nums1.Length - 1) || req.nums1[i] != 0)
                {
                    if (req.nums1[i + 1] > req.nums1[i])
                    {
                        var num1 = req.nums1[i];
                        var num2 = req.nums1[i + 1];

                        req.nums1[i + 1] = num1;
                        req.nums1[i] = num2;
                    }
                }
            }

        }

        [HttpPost("maxTest")]
        public int MajorityElement(int[] nums)
        {
            int count = 0;
            int candidate = 0;

            foreach (var num in nums)
            {
                if (count == 0)
                {
                    candidate = num;
                }

                count += (num == candidate) ? 1 : -1;
            }

            return candidate;
        }

        [HttpPost("containsDuplicate")]
        public bool ContainsDuplicate(int[] nums)
        {
            Array.Sort(nums);

            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] == nums[i - 1])
                    return true;
            }

            return false;
        }

        [HttpPost("uploadFromFile")]
        public async Task<IActionResult> UploadFromFile(IFormFile file)
        {
            string xmlContent;
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                xmlContent = await reader.ReadToEndAsync();
            }

            var exams = await _processingService.ProcessXml(xmlContent, null, ExamProcessingMode.Preview);

            return Ok(exams);
        }
    }
}
