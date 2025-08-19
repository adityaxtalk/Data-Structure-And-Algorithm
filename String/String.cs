using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Structure_And_Algorithm.String
{
    public static class String
    {
        /// <summary>
        /// Given a balanced string s of 'L' and 'R' characters. 
        /// https://leetcode.com/problems/split-a-string-in-balanced-strings/
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static int BalancedStringSplit(string s)
        {
            int trackString = 0, count = 0;
            foreach (char c in s)
            {
                if (c == 'R')
                {
                    trackString++;
                }
                else if (c == 'L')
                {
                    trackString--;
                }
                if (trackString == 0)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Given a string s, find the maximum frequency sum of vowels and consonants.
        /// https://leetcode.com/problems/find-most-frequent-vowel-and-consonant/
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static int MaxFreqSum(string s)
        {
            int maxConstant = 0, maxVowel = 0;
            var freqList = new int[26];
            var hashSet = new HashSet<char> {
            'a', 'e', 'i' , 'o', 'u'
        };

            foreach (char c in s)
            {
                freqList[c - 'a']++;
            }

            for (int i = 0; i < 26; i++)
            {
                if (freqList[i] > 0)
                {
                    char ch = (char)(i + 'a');
                    if (hashSet.Contains(ch))
                    {
                        maxVowel = Math.Max(maxVowel, freqList[i]);
                    }
                    else
                    {
                        maxConstant = Math.Max(maxConstant, freqList[i]);
                    }
                }
            }

            return maxVowel + maxConstant;
        }

        /// <summary>
        /// Find the number of jewels in stones.
        /// https://leetcode.com/problems/jewels-and-stones/
        /// </summary>
        /// <param name="jewels"></param>
        /// <param name="stones"></param>
        /// <returns></returns>
        public static int NumJewelsInStones(string jewels, string stones)
        {
            var set = new HashSet<char>();
            foreach (char c in jewels)
            {
                set.Add(c);
            }

            int count = 0;
            foreach (char c in stones)
            {
                if (set.Contains(c))
                {
                    count++;
                }
            }

            return count;
        }


        /// <summary>
        /// Find the length of the last word in a string.
        /// https://leetcode.com/problems/length-of-last-word/
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static int LengthOfLastWord(string s)
        {
            int n = s.Length - 1, count = 0;
            while (n >= 0)
            {
                if (s[n] != ' ')
                {
                    count++;
                }
                else if (count > 0)
                {

                    break;
                }
                n--;
            }


            return count;
        }

        /// <summary>
        /// Find the indices of words containing a specific character.
        /// https://leetcode.com/problems/find-words-containing-character/
        /// </summary>
        /// <param name="words"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        public static IList<int> FindWordsContaining(string[] words, char x)
        {
            var result = new List<int>();
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].IndexOf(x) != -1)
                {
                    result.Add(i);
                }

            }

            return result;
        }
    }
}
