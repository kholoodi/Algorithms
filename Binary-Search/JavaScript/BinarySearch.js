//The BinarySearch Algorithm 
function BinarySearch(arr, K) {
    //Declaring and initializing the upper (right) and lower (left) bounds of the array
    let lower = 0;
    let upper = arr.length - 1;
    let mid;
    while (upper >= lower) {
	//The midpoint  must be an intger variable 
        mid = Math.floor((upper + lower) / 2);
        if (arr[mid] == K){
          return "successful";
        }
	//Check if the target value is less than mid value. And base on the result, do the suitable changing for upper or lower
        else if (arr[mid] > K)
            upper = mid - 1;
        else
            lower = mid + 1;
    }
    return "unsuccessful";
}

A = new Array(2, 5, 7, 9, 12, 15, 18, 21);
let key0 = 12;
let key1 = 10;
let result = BinarySearch(A, key0);
console.log(result );
result = BinarySearch(A, key1);
console.log(result);