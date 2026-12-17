public class Solution {
    public int[] FinalPrices(int[] prices) {
        var stack = new Stack<Item>();
        var rez = new int[prices.Length];
        stack.Push(new(prices[0],0));
        for(int i=1;i<prices.Length;i++){
            if(prices[i]>stack.Peek().value) {
                stack.Push(new(prices[i],i));
                continue;
            }
            while(stack.Count!=0 && stack.Peek().value>=prices[i]){
                var item = stack.Pop();
                rez[item.index]=(item.value-prices[i]);
            }
            stack.Push(new(prices[i],i));

        }

          while(stack.Count!=0){
                var item = stack.Pop();
                rez[item.index]=(item.value);
            }
   
            return rez;
    }

    public record Item(int value,int index);
}
