#The BinarySearch Algorithm 
def BinarySearch(arr, K):
  #Declaring and initializing the upper (right) and lower (left) bounds of the list
  lower = 0
  upper = len(arr) - 1
  while lower <= upper:
    #Declaraiing an intger variable for the midpoint (it must be intger)
    mid = int ((lower + upper) / 2)
    #//Check the target value if equal the value in the mid 
    if arr[mid] == K:
      return "successful"
    #Check if the target value is less than mid value. And base on the result, do the suitable changing for upper or lower
    elif arr[mid] > K:
      upper  = mid - 1
    else:
      lower  = mid + 1
  
  return "unsuccessful"

if __name__ == '__main__':
  A = [2, 5, 7, 9, 12, 15, 18, 21]
  key0 = 12
  key1 = 10
  
  print(BinarySearch(A , key0))
  print(BinarySearch(A , key1))
      