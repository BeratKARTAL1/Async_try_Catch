
namespace Async_try_Catch
{
    internal class Program
    {
        class Result<T>
        {
            public bool IsSuccess { get; set; }
            public T? Data { get; set; }
            public string? Error { get; set; }
        }
        static async Task Main(string[] args)
        {

            
           
                Task<Result<string>> s1 = Sunucu1();
                Task<Result<string>> s2 = Sunucu2();
                Task<Result<string>> s3 = Sunucu3();
                Result<string>[] array = await Task.WhenAll(s1, s2, s3);
                foreach (var result in array)
                {
                    if (result.IsSuccess)
                    {
                        Console.WriteLine("BAŞARILI : "+result.Data);
                    }

                    else
                        { Console.WriteLine("HATA : "+result.Error); }

                }


        }



        static async Task<Result<string>> Sunucu1()
        {
            try
            {
                await Task.Delay(2000);
                return new Result<string>
                {
                    IsSuccess = true,
                    Data = "Sunucu 1:Veri geldi."
                };
            }
            catch (Exception ex)
            {
                {
                    return new Result<string>
                    {
                        IsSuccess = false,
                        Error = ex.Message
                    };
                }



            }
        }

            static async Task<Result<string>> Sunucu2()
            {

                try
                {
                    await Task.Delay(3000);
                    throw new Exception("Sunucu 2 cevap vermedi!");
                   

                }
                catch (Exception ex)
                {
                    return new Result<string>
                    {
                        IsSuccess = false,
                        Error = ex.Message
                    };
                
                }

            }

            static async Task<Result<string>> Sunucu3()
            {
                try
                {
                    await Task.Delay(1000);
                    return new Result<string>
                    {
                        IsSuccess = true,
                        Data = "Sunucu 3:Veri geldi."
                    };
                }
                catch (Exception ex)
                {
                    {
                        return new Result<string>
                        {
                            IsSuccess = false,
                            Error = ex.Message
                        };
                    }


                }
            }
        }
    }


